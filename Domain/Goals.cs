namespace Domain;

// Goals – value object for antall mål.
// Passer på regel 7: et heltall fra 0 til 99.
public class Goals
{
    public int Number { get; }

    private Goals(int number)
    {
        Number = number;
    }

    public static Result<Goals> Create(int input)
    {
        if (input < 0)
        {
            return Result<Goals>.Fail("Antall mål kan ikke være mindre enn 0.");
        }

        if (input > 99)
        {
            return Result<Goals>.Fail("Antall mål kan være høyst 99.");
        }

        return Result<Goals>.Success(new Goals(input));
    }
}
