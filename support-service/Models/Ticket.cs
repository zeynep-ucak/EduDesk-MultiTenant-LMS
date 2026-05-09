namespace SupportService.Models;

public class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid TenantId { get; set; } 
    public string StudentId { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    

    public int Urgency { get; set; } // 1: Düşük, 2: Normal, 3: Kritik
    public int TenantPlanMultiplier { get; set; } // 1: Devlet Üniversitesi, 2: Özel Üniversite
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime SlaDeadline { get; set; }

    public string IdempotencyKey { get; set; } = string.Empty;

    //Dinamik Öncelik Hesaplama Algoritması
    public double CalculatePriorityScore()
    {
       
        var remainingHours = (SlaDeadline - DateTime.UtcNow).TotalHours;
        
        
        if (remainingHours <= 0) return 9999.99;

        // Formül: (Aciliyet x Kurumun Plan Katsayısı) / Kalan Süre
        // Mantık: Süre azaldıkça biletin puanı fırlar ve sıranın en üstüne çıkar.
        return (Urgency * TenantPlanMultiplier) / remainingHours;
    }
}