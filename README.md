
# Movimiento - Físicas
## Experimentando con la física desde el editor.

#### Situación 1:
![Demo](situaciones/1.gif)<br>
El cubo cae, la esfera y el plano se quedan en el aire. El plano sostiene el cubo porque tiene collider.
#### Situación 2:
![Demo](situaciones/2.gif)<br>
El cubo y la esfera caen y el plano los sostiene.
#### Situación 3:
![Demo](situaciones/3.gif)<br>
El cubo cae, la esfera no cae porque es cinemática aunque tiene rigidbody. El plano no cae porque no tiene rigidbody pero sostiene al cubo porque tiene collider.
#### Situación 4:
![Demo](situaciones/4.gif)<br>
Todos los objetos caen al unísono porque tienen rigidbody.
#### Situación 5:
![Demo](situaciones/5.gif)<br>
Todos los objetos caen al unísono porque tienen rigidbody. Aunque la esfera tenga mayor masa, es irrelevante porque la masa no afecta a la velocidad de caída.
#### Situación 6:
![Demo](situaciones/6.gif)<br>
Todos los objetos caen al unísono porque tienen rigidbody. Aunque la esfera tenga mayor masa, es irrelevante porque la masa no afecta a la velocidad de caída.
#### Situación 7:
![Demo](situaciones/7.gif)<br>
Todos los objetos caen al unísono porque tienen rigidbody. La esfera cae más lento porque tiene mayor fricción.
#### Situación 8:
![Demo](situaciones/8.gif)<br>
El plano y el cubo caen al unísono. El cubo atraviesa a la esfera es trigger, por lo que deja pasar los objetos a través.
#### Situación 9:
![Demo](situaciones/9.gif)<br>
Todos los objetos caen al unísono porque tienen rigidbody. La esfera es trigger pero no llega a atravesar nada porque caen junto con los demás objetos.

## Ejercicios de físicas

#### Ejercicio 1
Se controla un personaje usando las teclas WASD o las flechas.  
El script obtiene el Rigidbody del objeto y en `FixedUpdate()` lee los ejes de entrada (`Horizontal` y `Vertical`).  
Luego aplica una fuerza con `AddForce()` para mover el personaje, combinando física con control directo.
![Ejercicio 1](ejercicios/1.gif)

#### Ejercicio 2
Se obtiene el Rigidbody y el material del objeto en `Start()`.  
En `OnCollisionEnter()`, se imprime el nombre del objeto colisionado con `Debug.Log()` y se cambia el color del material usando `Random.ColorHSV()`.
![Ejercicio 2](ejercicios/2.gif)

#### Ejercicio 4
Para los enemigos modificamos la Layer Collision Matrix, excluyendo el objeto con la tag "enemigo" todas las etiquetas menos "character". 
Para los recolectables modificamos el collider y lo ponemos en modo "isTrigger".
![Ejercicio 2](ejercicios/4.PNG)![Ejercicio 2](ejercicios/4a.PNG)![Ejercicio 2](ejercicios/4C.PNG)

#### Ejercicio 3
Se crearon cuatro scripts: uno principal que detecta triggers (`Ejercicio3`) y tres auxiliares para manejar cambios:  
- `Ejercicio3CharacterChange`: guarda el color original del personaje y permite cambiarlo y revertirlo.  
- `Ejercicio3LightChange`: guarda el color e intensidad de una luz, y permite cambiarlos y revertirlos.  
- `Ejercicio3B`: controla una variable de daño que aumenta mientras el personaje permanece dentro de la zona.
En `Ejercicio3`, al entrar en la zona (`OnTriggerEnter`) se llaman los métodos `Change()` de los scripts auxiliares, y al salir (`OnTriggerExit`) se llaman `Unchange()` para revertir los cambios.  
`Ejercicio3B` usa `Update()` para incrementar el daño solo mientras `isColliding` es verdadero.
![Ejercicio 3](ejercicios/3.gif)

#### Ejercicio 5
Se obtiene el Rigidbody del objeto en `Start()`.  
En `Update()` se detecta cuándo se pulsa la tecla X y se activa una bandera `xPressed`.  
En `FixedUpdate()`, si `xPressed` es verdadero, se aplica una fuerza aleatoria al Rigidbody usando `AddForce()` con `ForceMode.Impulse`, y luego se resetea la bandera.  
Esto permite lanzar los objetos y observar cómo reaccionan según el Physic Material aplicado.
![Ejercicio 5](ejercicios/5.gif)



