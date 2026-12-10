import './App.css'

import Header from './components/Header';
import Footer from './components/Footer';
import EmpList from './components/EmpList';

export default function App() {
  // UI:
  return (
    <div className='App'>
        <Header />
        <hr />
        <EmpList />
        <hr />
        <Footer />
    </div>
  )
}