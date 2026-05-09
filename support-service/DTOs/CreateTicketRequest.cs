namespace SupportService.DTOs;

public class CreateTicketRequest
{
    public string Subject { get; set; } = string.Empty;
    public int Urgency { get; set; } // 1: Düşük, 2: Normal, 3: Kritik
    public string IdempotencyKey { get; set; } = string.Empty; // Çift tıklama kilidi
}