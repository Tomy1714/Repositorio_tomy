
Console.WriteLine("Hello, World!");

// Crear instancias de médicos
Medicos medico1 = new Medicos
{
    id = 1,
    cedula = 123456789,
    nombre = "Dr. Juan Pérez",
    especialidad = "Veterinaria General",
    fechaIngreso = new DateTime(2020, 1, 15),
    disponibilidad = true
};

// Crear instancias de dueños
Dueños dueño1 = new Dueños
{
    id = 1,
    cedula = 987654321,
    nombre = "María Gómez",
    direccion = "Calle Principal 123",
    telefono = "555-1234",
    Mascotas = new List<Mascotas>()
};

// Crear instancias de mascotas
Mascotas mascota1 = new Mascotas
{
    id = 1,
    nombre = "Firulais",
    especie = "Perro",
    raza = "Labrador",
    edad = 3,
    dueño = dueño1.nombre,
    _dueño = dueño1
};
// Agregar la mascota al dueño
dueño1.Mascotas.Add(mascota1);
// Crear una consulta
Consulta consulta1 = new Consulta
{
    id = 1,
    fecha = DateTime.Now,
    motivo = "Vacunación anual",
    medico = medico1,
    mascota = mascota1,
    dueño = dueño1
};


public class Personas
{
    public int id { get; set; }
    public int cedula { get; set; }
    public string? nombre { get; set; }
    
}
public class Medicos : Personas
{
    public string? especialidad { get; set; }
    public DateTime fechaIngreso { get; set; }

    public bool disponibilidad { get; set; }
}


public class Dueños : Personas
{
    public string? direccion { get; set; }
    public string? telefono { get; set; }

    public List<Mascotas> Mascotas { get; set; } = new List<Mascotas>();
}

public class Mascotas
{
    public int id { get; set; }
    public string? nombre { get; set; }
    public string? especie { get; set; }
    public string? raza { get; set; }
    public int edad { get; set; }

    public string? dueño { get; set; }
    public Dueños? _dueño { get; set; }
}

public class Consulta
{
    public int id { get; set; }
    public DateTime fecha { get; set; }
    public string? motivo { get; set; }

    public Medicos? medico { get; set; }
    public Mascotas? mascota { get; set; }
    public Dueños? dueño { get; set; }
}