namespace ParEImparIF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            string resultado;

            Console.WriteLine("Ingresa un número");

            num = Convert.ToInt32(Console.ReadLine());

            if(num < 0)
            {
                resultado = "inválido";
            }else if(num % 2 == 0){
                resultado = "par";
            }else{
                resultado = "impar";
            }

            Console.WriteLine("El número es " + resultado);
        }
    }
}
