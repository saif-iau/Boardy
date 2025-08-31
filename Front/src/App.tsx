import "./App.css";
import { Link, Route, Routes } from "react-router-dom";
import Home from "./pages/Home";
import Login from "./pages/Login";
import Signup from "./pages/Signup";

function App() {
  return (
   <>
    <div className="header">
  
      <nav className="container">
        <h1 className="title">MyApp</h1>
        <div className="nav">
          <Link
            to="/"
            className="link"
          >
            Home
          </Link>
          <Link
            to="/signup"
            className="link"
          >
            Sign Up
          </Link>
          <Link
            to="/login"
            className="link"
          >
            Login
          </Link>
        </div>
      </nav>

      </div>

  
      <main className="main">
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/signup" element={<Signup />} />
          <Route path="/login" element={<Login />} />
        </Routes>
      </main></>
    
  );
}

export default App;
