using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// 1. Loan sınıfı
class Loan : IComparable<Loan>
{
    public string Title;
    public string Member;
    public DateTime LoanDate;

    // İade tarihi = ödünç tarihi + 14 gün
    public DateTime DueDate => LoanDate.AddDays(14);

    // BONUS: Loan'ları DueDate'e göre sıralamak için
    public int CompareTo(Loan other)
    {
        return DueDate.CompareTo(other.DueDate);
    }
}

class Program
{
    static void Main()
    {
        // 2. Üye adı ve kitap adını oku, Trim ile temizle
        Console.Write("Uye adi: ");
        string member = Console.ReadLine().Trim();

        Console.Write("Kitap adi: ");
        string title = Console.ReadLine().Trim();

        // 3. Kitap kodu kontrolü (ör: LIB-2026-0042)
        Console.Write("Kitap kodu (ornek: LIB-2026-0042): ");
        string code = Console.ReadLine().Trim();

        if (!code.StartsWith("LIB-"))
        {
            Console.WriteLine("Hata: Kod LIB- ile baslamali.");
            return;
        }

        string[] parts = code.Split('-');
        if (parts.Length != 3)
        {
            Console.WriteLine("Hata: Kod 3 parcadan olusmali.");
            return;
        }

        // Ödünç alma tarihi
        Console.Write("Odunc tarihi (dd.MM.yyyy): ");
        string loanText = Console.ReadLine().Trim();
        DateTime loanDate;
        if (!DateTime.TryParseExact(loanText, "dd.MM.yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out loanDate))
        {
            Console.WriteLine("Hata: Tarih formati yanlis.");
            return;
        }

        // 4. İade tarihi metin olarak alınır -> TryParseExact
        Console.Write("Iade tarihi (dd.MM.yyyy): ");
        string returnText = Console.ReadLine().Trim();
        DateTime returnDate;
        if (!DateTime.TryParseExact(returnText, "dd.MM.yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out returnDate))
        {
            Console.WriteLine("Hata: Tarih formati yanlis.");
            return;
        }

        // Loan nesnesini oluştur
        Loan loan = new Loan();
        loan.Title = title;
        loan.Member = member;
        loan.LoanDate = loanDate;

        // Geç kalınan gün sayısı
        int lateDays = (returnDate - loan.DueDate).Days;

        // 5. Gecikme ücreti: gün başına 5 TL (geç değilse 0)
        int fee = 0;
        if (lateDays > 0)
        {
            fee = lateDays * 5;
        }
        else
        {
            lateDays = 0;
        }

        // 6. StringBuilder ile makbuz
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("====== KUTUPHANE MAKBUZU ======");
        sb.AppendLine("Uye         : " + loan.Member);
        sb.AppendLine("Kitap       : " + loan.Title);
        sb.AppendLine("Kitap kodu  : " + code);
        sb.AppendLine("Odunc tarihi: " + loan.LoanDate.ToString("dd.MM.yyyy"));
        sb.AppendLine("Son tarih   : " + loan.DueDate.ToString("dd.MM.yyyy"));
        sb.AppendLine("Iade tarihi : " + returnDate.ToString("dd.MM.yyyy"));
        sb.AppendLine("Gec gun     : " + lateDays);
        sb.AppendLine("Gecikme ucreti: " + fee + " TL");
        sb.AppendLine("===============================");

        Console.WriteLine();
        Console.WriteLine(sb.ToString());

        // BONUS: Loan listesini DueDate'e göre sırala
        List<Loan> loans = new List<Loan>();
        loans.Add(loan);
        loans.Add(new Loan { Title = "Kitap A", Member = "Ali", LoanDate = new DateTime(2026, 3, 10) });
        loans.Add(new Loan { Title = "Kitap B", Member = "Ayse", LoanDate = new DateTime(2026, 1, 5) });

        loans.Sort(); // IComparable sayesinde DueDate'e göre sıralar

        Console.WriteLine("--- DueDate'e gore siralama ---");
        foreach (Loan l in loans)
        {
            Console.WriteLine(l.DueDate.ToString("dd.MM.yyyy") + " - " + l.Title + " (" + l.Member + ")");
        }
    }
}