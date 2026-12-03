using Sprint3.Models;

namespace Sprint3.DTOs
{
    public class DiciplinaDto
    {
        public int Id { get; set; }
        public Nota Materia { get; set; }
        public Professor MatriculaProfessor { get; set; }
    }
}
