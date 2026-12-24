import torch
import torch.nn.functional as F
from diffusers import StableDiffusionPipeline


class StableDiffusionSDS:
    def __init__(
        self,
        model_name: str,
        device: torch.device,
        guidance_scale: float = 50.0,
        min_step_percent: float = 0.02,
        max_step_percent: float = 0.98,
        local_files_only: bool = False,
    ):
        self.device = device
        self.guidance_scale = guidance_scale
        try:
            self.pipe = StableDiffusionPipeline.from_pretrained(
                model_name,
                torch_dtype=torch.float32,
                local_files_only=local_files_only,
                safety_checker=None,
                feature_extractor=None,
            ).to(device)
        except Exception as exc:
            raise RuntimeError(
                "Diffusion 模型加载失败。"
                "如果当前环境不能稳定访问 HuggingFace，请先把模型下载到本地，"
                "然后用 --sd_model 指向本地模型目录，并加上 --sd_local_files_only。"
                f" 当前模型参数为: {model_name}"
            ) from exc
        self.pipe.vae.requires_grad_(False)
        self.pipe.text_encoder.requires_grad_(False)
        self.pipe.unet.requires_grad_(False)
        self.vae = self.pipe.vae
        self.tokenizer = self.pipe.tokenizer
        self.text_encoder = self.pipe.text_encoder
        self.unet = self.pipe.unet
        self.scheduler = self.pipe.scheduler
        self.num_train_timesteps = self.scheduler.config.num_train_timesteps
        self.min_step = int(self.num_train_timesteps * min_step_percent)
        self.max_step = int(self.num_train_timesteps * max_step_percent)
        self.alphas = self.scheduler.alphas_cumprod.to(device)
        self.use_cfg = guidance_scale > 1.0

    @torch.no_grad()
    def encode_text(self, prompt: str):
        prompts = [prompt, ""] if self.use_cfg else [prompt]
        text_inputs = self.tokenizer(
            prompts,
            padding="max_length",
            max_length=self.tokenizer.model_max_length,
            truncation=True,
            return_tensors="pt",
        )
        input_ids = text_inputs.input_ids.to(self.device)
        return self.text_encoder(input_ids)[0]

    @torch.no_grad()
    def encode_text_with_view(self, prompt: str, theta: float, phi: float):
        """根据相机角度生成视角条件 prompt (DreamFusion 方式)。"""
        import math
        phi_deg = math.degrees(phi)
        theta_deg = math.degrees(theta) % 360
        if phi_deg < 60:
            view_text = "overhead view of"
        elif phi_deg > 120:
            view_text = "bottom view of"
        elif theta_deg < 45 or theta_deg > 315:
            view_text = "front view of"
        elif 135 < theta_deg < 225:
            view_text = "back view of"
        else:
            view_text = "side view of"
        view_prompt = f"{view_text} {prompt}"
        return self.encode_text(view_prompt)

    def encode_image(self, image: torch.Tensor):
        image = image * 2.0 - 1.0
        posterior = self.vae.encode(image).latent_dist
        latents = posterior.sample() * self.vae.config.scaling_factor
        return latents

    def __call__(self, image: torch.Tensor, text_embeddings: torch.Tensor):
        image = F.interpolate(image, size=(512, 512), mode="bilinear", align_corners=False)
        latents = self.encode_image(image)
        timestep = torch.randint(self.min_step, self.max_step + 1, (latents.shape[0],), device=self.device).long()
        noise = torch.randn_like(latents)
        noisy_latents = self.scheduler.add_noise(latents, noise, timestep)
        if self.use_cfg:
            latent_model_input = torch.cat([noisy_latents] * 2, dim=0)
            timestep_input = torch.cat([timestep] * 2, dim=0)
            noise_pred = self.unet(latent_model_input, timestep_input, encoder_hidden_states=text_embeddings).sample
            noise_pred_text, noise_pred_uncond = noise_pred.chunk(2)
            noise_pred = noise_pred_uncond + self.guidance_scale * (noise_pred_text - noise_pred_uncond)
        else:
            noise_pred = self.unet(noisy_latents, timestep, encoder_hidden_states=text_embeddings).sample
        weight = (1.0 - self.alphas[timestep]).reshape(-1, 1, 1, 1)
        grad = weight * (noise_pred - noise)
        grad = torch.nan_to_num(grad)
        target = (latents - grad).detach()
        return 0.5 * F.mse_loss(latents, target, reduction="sum") / latents.shape[0]
