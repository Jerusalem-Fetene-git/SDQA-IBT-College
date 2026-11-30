import Header from './components/header/Header';
import Main from './components/main/Main';
import './App.css';
//import Main from './components/main/Main.jsx'
// Note the lowercase 'c' in components and lowercase 'm' in main

function App() {
  return (
    <div className="app">
      <Header />
      <Main />
      <Products />
    </div>
  );
}

export default App;