namespace Database.Servives;

public class MathService
{
    private readonly AdvancedMathService advancedMathService;
    private readonly Aljabra aljabra;

    public MathService(AdvancedMathService advancedMathService,Aljabra aljabra)
    {
        this.advancedMathService = advancedMathService;
        this.aljabra = aljabra;
    }
    public int Sum(int a, int b)
    {
        return a + b;
    }

    public int Sub(int a, int b)
    {
        return a - b;
    }

    
    public int Mul(int a, int b)
    {
        return advancedMathService.Mul(a, b);
    }

    public int Div(int a, int b)
    {
        return advancedMathService.Div(a, b);
    }
    
     public int Power(int a, int b)
    {
        return aljabra.Power(a, b);
    }
}

public class AdvancedMathService
{
    public int Mul(int a, int b)
    {
        return a * b;
    }

    public int Div(int a, int b)
    {
        return a / b;
    }
}

public class Aljabra
{

    public int Power(int a, int b)
    {
        return (int)Math.Pow(a, b);
    }
    
}