using SistemaGimnasio.Modelos;
//• Se pueden asignar rutinas a usuarios.
//• Se puede crear una rutina agregando ejercicios.
//• Se puede verificar que un entrenador tiene usuarios asignados.
//• Se pueden asignar rutinas al usuario.
//• Se pueden asignar usuarios al entrenador

namespace SistemaGimnasio.Test
{
    public class UsuarioTests
    {
        [Fact]
        public void AsignarRutinaAUsuario_DeberiaAsignarRutinaCorrectamente()
        {
            // Arrange. Propiedades y variables
            Usuario usuario = new Usuario("Juan Perez", 25,"Fuerza");
            Rutina rutina = new Rutina("Rutina de Fuerza",90);


            //Act. Constructores y llamados a métodos
            usuario.AsignarRutina(rutina);

            // Assert. Verificaciones
            Assert.Equal("Rutina de Fuerza", usuario.RutinaAsiganada.Nombre);

        }
    }
}