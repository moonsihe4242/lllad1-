Console.WriteLine("Введите четырехзначное число");
int number=Convert.ToInt32(Console.ReadLine());
    if(number<1000||number>9999);
{
    Console.WriteLine("Число должно быть четырехзначным");
}
int adc1 = number/1000;
int adc2 = number/100%10;  
int adc3 = number/10%10;
int adc4 = number%10;
int sum = adc1  * adc2  * adc3 * adc4;
Console.WriteLine(sum);