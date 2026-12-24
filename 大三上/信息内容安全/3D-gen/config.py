from dataclasses import dataclass


@dataclass
class TrainConfig:
    image_path: str
    prompt: str = "a 3D object"
    output_dir: str = "outputs"
    device: str = "cuda"
    seed: int = 42
    image_size: int = 128
    train_steps: int = 3000
    batch_rays: int = 4096
    lr: float = 1e-3
    near: float = 0.8
    far: float = 3.0
    radius: float = 2.0
    fov: float = 49.1
    num_samples: int = 64
    num_importance: int = 0
    front_weight: float = 1.0
    mask_weight: float = 0.1
    opacity_reg_weight: float = 1e-3
    entropy_reg_weight: float = 1e-4
    distortion_weight: float = 1.0
    orientation_weight: float = 1e-2
    random_view_weight: float = 0.05
    sds_weight: float = 0.1
    use_sds: bool = False
    sd_model: str = "stable-diffusion-v1-5/stable-diffusion-v1-5"
    sd_local_files_only: bool = False
    sds_guidance_scale: float = 50.0
    sds_min_step_percent: float = 0.02
    sds_max_step_percent: float = 0.98
    save_interval: int = 250
    mesh_resolution: int = 128
    density_threshold: float = 10.0
