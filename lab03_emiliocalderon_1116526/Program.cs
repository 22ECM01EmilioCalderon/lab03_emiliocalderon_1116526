
string nombreEstudiante;
string nombreCurso;

Console.Write("Escriba el nombre del estudiante: ");
nombreEstudiante = Console.ReadLine();
Console.Write("Escriba el nombre del curso: ");
nombreCurso = Console.ReadLine();

Console.WriteLine("\n datos ingresados");

Console.WriteLine("Estudiante: " + nombreEstudiante);
Console.WriteLine("Curso: " + nombreCurso);

Console.WriteLine("\n Mensaje:");
Console.WriteLine("Hola " + nombreEstudiante+ ", te deseo muchos extitos en " + nombreCurso + " sigue esforzandote tu puedes, ANIMO!!");

Console.WriteLine("\n presione cuaquier tecla para salir");
Console.ReadKey();