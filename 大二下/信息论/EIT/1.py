# 基于Transformer的密码生成模型
import torch
from transformers import GPT2LMHeadModel, GPT2Tokenizer
model = GPT2LMHeadModel.from_pretrained('microsoft/deberta-v3-base')
tokenizer = GPT2Tokenizer.from_pretrained('microsoft/deberta-v3-base')

def generate_ai_password(prompt="SecureP@ss"):
    inputs = tokenizer(prompt, return_tensors="pt")
    outputs = model.generate(
        inputs.input_ids,
        max_length=16,
        do_sample=True,
        top_p=0.95,
        temperature=1.2,
        pad_token_id=tokenizer.eos_token_id
    )
    return tokenizer.decode(outputs[0], skip_special_tokens=True)

generate_ai_password()