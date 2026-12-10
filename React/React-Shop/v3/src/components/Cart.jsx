import Button from "react-bootstrap/Button";
import Table from "react-bootstrap/Table";

export default function Cart({cart, setCart}) {
  let sum = cart.reduce(
    (accumulator, currentValue) =>
      accumulator + currentValue.product.price * currentValue.count,
    0
  );

  function deleteProduct(id) {
    setCart(cart.filter((element) => element.product.id !== id));

    console.log("Deleted");
  }

  function incrementCount(element) {
    for (let i = 0; i < cart.length; i++) {
      if (cart[i].product.id === element.product.id) {
        let newCart = [...cart];

        newCart[i].count++;
        setCart(newCart);
      }
    }
  }

  function decrementCount(element) {
    for (let i = 0; i < cart.length; i++) {
      if (cart[i].product.id === element.product.id) {
        let newCart = [...cart];

        newCart[i].count--;
        setCart(newCart);
      }
    }
  }

  return (
    <>
      {cart.length !== 0 ? (
        <Table striped bordered hover variant="dark">
          <thead>
            <tr>
              <th>#</th>
              <th>Name</th>
              <th>Price</th>
              <th>Count</th>
              <th> </th>
            </tr>
          </thead>
          <tbody>
            {cart.map((e, i) => (
              <tr key={e.product.id}>
                <td>{i + 1}</td>
                <td>{e.product.name}</td>
                <td>{e.product.price}</td>
                <td>
                  <Button
                    onClick={() => {
                      decrementCount(e);
                    }}
                  >
                    -
                  </Button>
                  {e.count}
                  <Button
                    onClick={() => {
                      incrementCount(e);
                    }}
                  >
                    +
                  </Button>
                </td>
                <td>
                  <Button
                    variant="danger"
                    onClick={() => {
                      deleteProduct(e.product.id);
                    }}
                  >
                    x
                  </Button>
                </td>
              </tr>
            ))}
          </tbody>
        </Table>
      ) : (
        <p>There is no product in cart!</p>
      )}

      <p>Total: {sum.toFixed(2)}$</p>
    </>
  );
}
