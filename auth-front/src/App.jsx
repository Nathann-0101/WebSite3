import { useState } from "react";
import "./App.css";

function App() {
  const [esLogin, setEsLogin] = useState(true);
  const [nombre, setNombre] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [mensaje, setMensaje] = useState("");
  const [tokenRecibido, setTokenRecibido] = useState("");
  
  // Guardará la información del perfil corporativo seguro de C#
  const [datosDashboard, setDatosDashboard] = useState(null);

  const API_BASE_URL = "/api";

  const handleSubmit = async (e) => {
    e.preventDefault();
    setMensaje("");
    setDatosDashboard(null); 
    
    const endpoint = esLogin ? `${API_BASE_URL}/auth/login` : `${API_BASE_URL}/auth/register`;
    const cuerpo = esLogin ? { email, password } : { nombre, email, password };

    try {
      const response = await fetch(endpoint, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(cuerpo),
      });

      const data = await response.json();

      if (!response.ok) {
        throw new Error(data.mensaje || "Algo salió mal");
      }

      if (esLogin && data.token) {
        setTokenRecibido(data.token);
        localStorage.setItem("mi_token_jwt", data.token); 
        setMensaje("¡Autenticación Exitosa! Token JWT guardado de forma segura.");
      } else {
        setMensaje(data.mensaje);
      }
    } catch (error) {
      setMensaje(error.message);
    }
  };

  // Consulta al endpoint protegido de C#
  const consultarDashboard = async () => {
    setMensaje("");
    const token = localStorage.getItem("mi_token_jwt"); 

    try {
      const response = await fetch(`${API_BASE_URL}/dashboard/datos-seguros`, {
        method: "GET",
        headers: {
          "Content-Type": "application/json",
          "Authorization": `Bearer ${token}` 
        }
      });

      if (response.status === 401) {
        throw new Error("❌ Acceso Denegado (401): No se proporcionó un token válido.");
      }

      const data = await response.json();
      setDatosDashboard(data); 
    } catch (error) {
      setMensaje(error.message);
      setDatosDashboard(null);
    }
  };

  const cerrarSesion = () => {
    localStorage.removeItem("mi_token_jwt");
    setTokenRecibido("");
    setDatosDashboard(null);
    setMensaje("Sesión destruida. El token ha sido eliminado del almacenamiento local.");
  };

  return (
    <div className="auth-container">
      <h2>{esLogin ? "Plataforma C# - Iniciar Sesión" : "Plataforma C# - Registro de Miembros"}</h2>
      
      {!tokenRecibido ? (
        <>
          <form onSubmit={handleSubmit}>
            {!esLogin && (
              <div className="form-group">
                <label>Nombre Completo:</label>
                <input type="text" value={nombre} onChange={(e) => setNombre(e.target.value)} required />
              </div>
            )}

            <div className="form-group">
              <label>Correo Institucional:</label>
              <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
            </div>

            <div className="form-group">
              <label>Contraseña de Acceso:</label>
              <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
            </div>

            <button type="submit" className="btn-primary">
              {esLogin ? "Autenticarse" : "Registrar Nuevo Miembro"}
            </button>
          </form>

          <button className="btn-switch" onClick={() => { setEsLogin(!esLogin); setMensaje(""); setTokenRecibido(""); }}>
            {esLogin ? "¿No eres miembro activo? Regístrate aquí" : "¿Ya tienes credenciales? Inicia Sesión"}
          </button>
        </>
      ) : (
        <div className="logged-box">
          <p>🟢 Conexión establecida con el servidor seguro de C#.</p>
          <button onClick={consultarDashboard} className="btn-secure">
            🔓 Solicitar Datos Protegidos por JWT
          </button>
          <button onClick={cerrarSesion} className="btn-danger">
            Desconectar y Destruir Token
          </button>
        </div>
      )}

      {mensaje && <div className="alert-box">{mensaje}</div>}
      
      {/* Información del Sistema Empresarial Protegido */}
      {datosDashboard && (
        <div className="dashboard-box">
          <h4>🏛️ Respuesta del Servidor de Aplicaciones (.NET):</h4>
          <p><strong>Estado del Endpoint:</strong> {datosDashboard.mensaje}</p>
          <p><strong>Clase Solicitante:</strong> {datosDashboard.solicitante}</p>
          <p><strong>Nivel de Acceso:</strong> {datosDashboard.nivelAcceso}</p>
        </div>
      )}

      {tokenRecibido && (
        <div className="token-box">
          <h3>🎫 Token JWT en Memoria Local:</h3>
          <p>{tokenRecibido}</p>
        </div>
      )}
    </div>
  );
}

export default App;