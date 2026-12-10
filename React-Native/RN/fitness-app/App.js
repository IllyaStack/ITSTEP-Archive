import StackNavigator from "./navigator/StackNavigator";
import FitnessContextProvider from './data-context/FitnessContext';

export default function App() {
  return (
    <FitnessContextProvider>
        <StackNavigator />
    </FitnessContextProvider>
  );
}