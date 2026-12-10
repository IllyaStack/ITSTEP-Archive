import AddForm from "../components/AddForm";
import Cart from "../components/Cart";
import ModalHOC from "../hoc/ModalHOC";
import { useContext } from "react";
import { ProductContext } from "../context";

import { addProduct, changeProduct } from "../store/ProductSlice";
import { useSelector } from "react-redux";
import { selectModalisShowByType } from "../store/ModalSlice/selectors";

const Modals = () => {
  //const { addProduct, changeProduct } = useContext(ProductContext);

  const addModalShow = useSelector(selectModalisShowByType("add"));
  const cartModalShow = useSelector(selectModalisShowByType("cart"));
  const editModalShow = useSelector(selectModalisShowByType("edit"));

  const AddModal = ModalHOC({
    type: "add",
    headerText: "Add new product",
    childComponent: <AddForm submitHandler={addProduct} />,
  });
  const CartModal = ModalHOC({
    type: "cart",
    headerText: "Cart",
    childComponent: <Cart />,
  });
  const EditModal = ModalHOC({
    type: "edit",
    headerText: "Update product",
    childComponent: <AddForm submitHandler={changeProduct} />,
  });

  return (
    <>
      {addModalShow && <AddModal />}
      {cartModalShow && <CartModal />}
      {editModalShow && <EditModal />}
    </>
  );
};

export default Modals;
