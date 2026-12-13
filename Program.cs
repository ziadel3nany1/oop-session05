namespace oop_session05
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Question 1 || Object Copying

            #region A
            //a.What happens when you assign one object variable to another object variable?
            // When you assign one object variable to another object variable, both variables will reference the same object in memory.
            #endregion

            #region B
            //b.Does assigning one object to another create a new object? Explain.
            // No, assigning one object to another does not create a new object.
            // It simply creates a new reference to the same object in memory.
            #endregion

            #region C
            //c.What is the difference between copying an object and copying its reference?
            // Copying an object creates a new instance of the object with the same values,
            // while copying its reference simply creates a new reference to the same object in memory.
            #endregion

            #endregion

            #region Question 2 || Shallow Copy vs Deep Copy

            #region A
            //a.What is a Shallow Copy?
            // A shallow copy creates a new object that is a copy of the original object.
            #endregion

            #region B
            //b.What is a Deep Copy?
            // A deep copy creates a new object that is a copy of the original object and all the objects it references.
            #endregion

            #region C
            //c.What happens to reference-type members when a Shallow Copy is created?
            // When a shallow copy is created, the reference-type members of the original object are not copied.
            #endregion

            #region D
            //d.What happens to reference-type members when a Deep Copy is created?
            // When a deep copy is created, the reference-type members of the original object are also copied.
            #endregion

            #region E
            //e. Give one situation where Deep Copy would be safer than Shallow Copy.
            // when you want to create a copy of an object that has reference-type members.
            #endregion
            #endregion

            #region Question 3 || Static Members

            #region A
            //a.What is a static field, and how is it different from an instance field?
            // A static field is a field that belongs to the class itself, rather than to any specific instance of the class.
            #endregion

            #region B
            //b.What is a static method? Can a static method directly access instance members?
            // A static method is a method that belongs to the class itself, rather than to any specific instance of the class.
            #endregion

            #region C
            //c.What is a static constructor, and when is it executed?
            // A static constructor is a special constructor that is used to initialize static members of a class.
            #endregion

            #region D
            //d.What is a static class? Can you create an object from a static class?
            // A static class is a class that cannot be instantiated and can only contain static members.
            #endregion

            #endregion

            #region Question 4 || Extension Methods

            #region A
            //a.What is an Extension Method?
            //Is a special kind of static method that allows you to add new methods to existing types without modifying the original type or creating a new derived type.
            #endregion

            #region B
            //b.What keyword must be used in the first parameter of an extension method?
            // The first parameter of an extension method must be preceded by the this keyword.
            #endregion

            #region C
            //c.Where must an extension method be declared?
            // An extension method must be declared in a static class.
            #endregion

            #region D
            //d.Can an extension method access private members of the class it extends?
            // No, an extension method cannot access private members of the class it extends.
            #endregion

            #endregion

            #region Question 5 || Partial Classes and Methods

            #region A
            //a.What is a Partial Class?
            //Is a class that can be split into multiple files, allowing for better organization and collaboration in large projects.
            #endregion

            #region B
            //b.Why would a developer split one class into multiple files?
            //To improve code organization, readability, and maintainability.
            #endregion

            #region C
            //c.What is a Partial Method?
            //Is a method that can be defined in one part of a partial class and implemented in another part of the same partial class.
            #endregion

            #region D
            //d.What happens if a declared partial method has no implementation?
            // If a declared partial method has no implementation, it will be ignored by the compiler and will not generate any code.
            #endregion

            #endregion

            #endregion
        }
    }
}