Console.WriteLine("Hello, World!");
Console.WriteLine("\n------------------------------------\n");
/*
Módulo 1: Condicionales (if, else if, else e if anidados)
Ejercicio 1: Calificador de Rangos (Básico)
Contexto: Un sistema necesita clasificar el nivel de un jugador según su puntaje actual en una partida.

Consigna:
Crea un método o bloque de código que tome una variable entera llamada puntaje e imprima por consola el rango correspondiente según las siguientes reglas:

Si el puntaje es menor a 0, debe imprimir: "Puntaje inválido"

Si el puntaje está entre 0 y 49 (inclusive), debe imprimir: "Rango Bronce"

Si el puntaje está entre 50 y 89 (inclusive), debe imprimir: "Rango Plata"

Si el puntaje es 90 o más, debe imprimir: "Rango Oro"
*/
void mostrarPuntaje(string texto)
{
Console.WriteLine($"{texto}");
}

string mejorPuntaje(int puntaje)
 {

   if(puntaje >= 0 &&  puntaje <= 49)
  {
     return "Rango Bronce";
  }
   else if(puntaje >= 50 &&  puntaje <= 89)
  {
    return "Rango Plata";
  }
   else if(puntaje >= 90)
  {
    return "Rango Oro";
  }
  else
  {
    return "Puntaje invalido";
  }

}

//Repuesta:
string resultado =  mejorPuntaje(20);
mostrarPuntaje($"El puntajeo obtenido es: {resultado}");

Console.WriteLine("\n------------------------------------\n");

/*

Módulo 1: Condicionales (Nivel 2 - if anidados)
Ejercicio 2: Sistema de Acceso a Servidor VIP
Contexto: Estás programando el filtro de entrada para los servidores de un juego online. Necesitas verificar varias condiciones en cadena antes de dejar entrar a un jugador.

Consigna:
Crea un método llamado ValidarAcceso que reciba tres parámetros: bool estaBaneado, bool suscripcionActiva y int edad. El método debe devolver un string siguiendo estrictamente esta jerarquía (usando if anidados):

Primero, verifica si el jugador está baneado (estaBaneado == true).

Si lo está, devuelve: "Acceso denegado: Cuenta baneada"

Si no está baneado, verifica si su suscripción está activa.

Si no tiene la suscripción activa, devuelve: "Acceso denegado: Requiere suscripción"

Si la suscripción sí está activa, por último evalúa su edad:

Si tiene 18 años o más, devuelve: "Acceso total concedido"

Si tiene menos de 18 años, devuelve: "Acceso parcial: Modo control parental"

*/
void mostrarMensaje(string texto)
{
Console.WriteLine($"[LOG]:{texto}");
}

string ValidarAcceso(bool estaBaneado, bool suscripcionActiva,  int edad)
{

//1- Primero, verifica si el jugador está baneado (estaBaneado == true).
  if(estaBaneado == true)
  {
       return "Acceso denegado: Cuenta baneada";
   }else {
//2- Si no está baneado, verifica si su suscripción está activa.
      if(suscripcionActiva == false) {
        return "Acceso denegado: Requiere suscripción";
     }else{
//3- Si la suscripción sí está activa, por último evalúa su edad:
          if (edad >=18){
              return "Acceso total concedido";
          }else{
              return "Acceso parcial: Modo control parental";
          }
      }
   }
}

//Respuesta:
string resultado2 = ValidarAcceso( false, true, 25);
mostrarMensaje($"Tu {resultado2}");
