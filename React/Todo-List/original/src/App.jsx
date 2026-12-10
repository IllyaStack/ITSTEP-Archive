import Header from './components/Header';
import Footer from './components/Footer';
import TodoSection from './components/TodoSection';
import { useState } from 'react';

function App (){

  return(
  <>
    <Header />
      <TodoSection/>
    <Footer />
  </>
  )
};

export default App;
