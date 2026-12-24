import torch
from torch import nn
import torch.nn.functional as F


class PositionalEncoding(nn.Module):
    def __init__(self, in_dim: int, num_freqs: int, include_input: bool = True):
        super().__init__()
        self.in_dim = in_dim
        self.num_freqs = num_freqs
        self.include_input = include_input
        self.register_buffer("freq_bands", 2.0 ** torch.arange(num_freqs).float())
        self.out_dim = in_dim * (int(include_input) + 2 * num_freqs)

    def forward(self, x: torch.Tensor) -> torch.Tensor:
        x_encoded = []
        if self.include_input:
            x_encoded.append(x)
        angles = x[..., None, :] * self.freq_bands[:, None] * torch.pi
        x_encoded.append(torch.sin(angles).flatten(-2))
        x_encoded.append(torch.cos(angles).flatten(-2))
        return torch.cat(x_encoded, dim=-1)


class NeRF(nn.Module):
    def __init__(
        self,
        hidden_dim: int = 128,
        hidden_layers: int = 4,
        pos_freqs: int = 10,
        dir_freqs: int = 4,
        density_bias: float = -1.0,
    ):
        super().__init__()
        self.pos_encoder = PositionalEncoding(3, pos_freqs)
        self.dir_encoder = PositionalEncoding(3, dir_freqs)
        self.density_bias = density_bias

        pos_dim = self.pos_encoder.out_dim
        dir_dim = self.dir_encoder.out_dim

        layers = []
        in_dim = pos_dim
        for _ in range(hidden_layers):
            layers.append(nn.Linear(in_dim, hidden_dim))
            layers.append(nn.SiLU())
            in_dim = hidden_dim
        self.trunk = nn.Sequential(*layers)
        self.sigma_head = nn.Linear(hidden_dim, 1)
        self.feature_head = nn.Linear(hidden_dim, hidden_dim)
        self.color_head = nn.Sequential(
            nn.Linear(hidden_dim + dir_dim, hidden_dim // 2),
            nn.SiLU(),
            nn.Linear(hidden_dim // 2, 3),
            nn.Sigmoid(),
        )

    def forward(self, points: torch.Tensor, directions: torch.Tensor):
        points_flat = points.reshape(-1, 3)
        directions_flat = directions.reshape(-1, 3)
        encoded_points = self.pos_encoder(points_flat)
        features = self.trunk(encoded_points)
        sigma = F.softplus(self.sigma_head(features) + self.density_bias)
        encoded_dirs = self.dir_encoder(F.normalize(directions_flat, dim=-1))
        colors = self.color_head(torch.cat([self.feature_head(features), encoded_dirs], dim=-1))
        colors = colors.reshape(*points.shape[:-1], 3)
        sigma = sigma.reshape(*points.shape[:-1])
        return colors, sigma

    def density(self, points: torch.Tensor) -> torch.Tensor:
        points_flat = points.reshape(-1, 3)
        encoded_points = self.pos_encoder(points_flat)
        features = self.trunk(encoded_points)
        sigma = F.softplus(self.sigma_head(features) + self.density_bias)
        return sigma.reshape(*points.shape[:-1])

    def density_with_normal(self, points: torch.Tensor):
        """返回密度和法线（密度场梯度方向），用于 orientation loss。"""
        points_flat = points.reshape(-1, 3).requires_grad_(True)
        encoded_points = self.pos_encoder(points_flat)
        features = self.trunk(encoded_points)
        sigma = F.softplus(self.sigma_head(features) + self.density_bias)
        grad = torch.autograd.grad(
            sigma.sum(), points_flat, create_graph=True,
        )[0]
        normal = -F.normalize(grad, dim=-1, eps=1e-6)
        return sigma.reshape(*points.shape[:-1]), normal.reshape(*points.shape[:-1], 3)
