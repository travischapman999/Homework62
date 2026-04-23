using Homework62;
public class Program
{
	static void Main()
	{
		int health = 100;
		Console.WriteLine("Original health:" + health);
		TakeDamage(health);
		Console.WriteLine("After method:" + health);
		Character character = new Character();
		character.Health = 100;
		Console.WriteLine("Original health:" + character.Health);
		DamageCharacter(character);
		Console.WriteLine("After method:" + character.Health);

	}
	static void TakeDamage(int hp)
	{
		hp -= 20;
		Console.WriteLine("Inside method:" + hp);
	}
	static void DamageCharacter(Character c)
	{
		c.Health -= 20;
		Console.WriteLine("Insinde method" + c.Health);
	}
}
// the first one doesn't change because we passed in a
// copy of the value but in the character we passed
// in a reference to the character so we were accessing
// the direct health.

//the value type(int) is the one that is stored on
//the stack where as the refernce type is stored on
//the heap