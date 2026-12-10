import ProductList from "../components/ProductList";

const Catalog = ({ setShowModalEdit }) => {
	return (
		<div className="container my-5">
			<h1 className="text-center">Catalog</h1>
			<ProductList setShowModal={setShowModalEdit} />
		</div>
	);
};

export default Catalog;
