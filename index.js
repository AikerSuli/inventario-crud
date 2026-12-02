const express = require('express');

const app = express();
const PUERTO = process.env.PORT || 3000;

app.use(express.json());
app.use(express.static(__dirname + '/public'));

// Usuario de prueba para iniciar sesión
const USUARIO = 'admin';
const CLAVE = 'Admin123';

// Lista de productos (se guarda en memoria)
let productos = [
  { id: 1, nombre: 'Teclado', precio: 25, stock: 10 },
  { id: 2, nombre: 'Mouse', precio: 15, stock: 20 },
  { id: 3, nombre: 'Monitor', precio: 180, stock: 5 }
];
let siguienteId = 4;

// Revisa los datos del producto. Devuelve el mensaje de error o null si están bien
function validarProducto(datos) {
  const nombre = (datos.nombre || '').trim();
  if (nombre === '' || datos.precio === '' || datos.stock === '' ||
      datos.precio === undefined || datos.stock === undefined) {
    return 'Todos los campos son obligatorios';
  }
  if (nombre.length < 2 || nombre.length > 50) {
    return 'El nombre debe tener entre 2 y 50 caracteres';
  }
  const precio = Number(datos.precio);
  if (isNaN(precio) || precio < 0.01 || precio > 100000) {
    return 'El precio debe estar entre 0.01 y 100000';
  }
  const stock = Number(datos.stock);
  if (!Number.isInteger(stock) || stock < 0 || stock > 10000) {
    return 'El stock debe ser un número entero entre 0 y 10000';
  }
  return null;
}

// Iniciar sesión
app.post('/login', (req, res) => {
  const usuario = (req.body.usuario || '').trim();
  const clave = req.body.clave || '';

  if (usuario === '' || clave === '') {
    return res.status(400).json({ mensaje: 'Usuario y contraseña son obligatorios' });
  }
  if (usuario.length < 3 || usuario.length > 20) {
    return res.status(400).json({ mensaje: 'El usuario debe tener entre 3 y 20 caracteres' });
  }
  if (clave.length < 6 || clave.length > 20) {
    return res.status(400).json({ mensaje: 'La contraseña debe tener entre 6 y 20 caracteres' });
  }
  if (usuario !== USUARIO || clave !== CLAVE) {
    return res.status(401).json({ mensaje: 'Usuario o contraseña incorrectos' });
  }
  res.json({ usuario });
});

// Listar productos
app.get('/productos', (req, res) => {
  res.json(productos);
});

// Crear un producto
app.post('/productos', (req, res) => {
  const error = validarProducto(req.body);
  if (error) {
    return res.status(400).json({ mensaje: error });
  }
  const producto = {
    id: siguienteId++,
    nombre: req.body.nombre.trim(),
    precio: Number(req.body.precio),
    stock: Number(req.body.stock)
  };
  productos.push(producto);
  res.status(201).json(producto);
});

// Editar un producto
app.put('/productos/:id', (req, res) => {
  const producto = productos.find(p => p.id === Number(req.params.id));
  if (!producto) {
    return res.status(404).json({ mensaje: 'Producto no encontrado' });
  }
  const error = validarProducto(req.body);
  if (error) {
    return res.status(400).json({ mensaje: error });
  }
  producto.nombre = req.body.nombre.trim();
  producto.precio = Number(req.body.precio);
  producto.stock = Number(req.body.stock);
  res.json(producto);
});

// Eliminar un producto
app.delete('/productos/:id', (req, res) => {
  const existe = productos.some(p => p.id === Number(req.params.id));
  if (!existe) {
    return res.status(404).json({ mensaje: 'Producto no encontrado' });
  }
  productos = productos.filter(p => p.id !== Number(req.params.id));
  res.json({ mensaje: 'Producto eliminado correctamente' });
});

app.listen(PUERTO, () => {
  console.log(`Servidor funcionando en http://localhost:${PUERTO}`);
});
