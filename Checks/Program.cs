using Domain;

// Denne testen viser at oppsettet virker. Bytt den ut med dine egne i steg 1.
Result<int> rejected = Result<int>.Fail("Dette er et avslag.");
Check("Et avslag er ikke vellykket", rejected.IsSuccess == false);
Check("Et avslag har feilkoden invalid", rejected.ErrorCode == "invalid");

static void Check(string description, bool isOk)
{
    string status = isOk ? "OK  " : "FEIL";
    Console.WriteLine($"{status} {description}");
}
