import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import axios from "axios";

const API_URL = import.meta.env.VITE_SERVER_API;

export const fetchProducts = createAsyncThunk(
	"products/fetchProducts",
	async (dataFromDispatch, { rejectWithValue }) => {
		try {
			const { data } = await axios.get(API_URL);
			return data;
		} catch (err) {
			return rejectWithValue(err.message);
		}
	}
);

export const productSlice = createSlice({
	name: "products",
	initialState: { data: [], status: "", error: "", changingProduct: null },
	reducers: {
		deleteProduct: (state, action) => {
			state.products = state.products.filter(
				(elem) => elem.id !== action.payload
			);
		},

		changeProduct: (state, action) => {
			state.products = state.products.map((elem) =>
				elem.id === action.payload.id ? action.payload : elem
			);
		},

		updateChangingProduct: (state, action) => {
			if (action.payload === null) {
				state.changingProduct = null;
			} else {
				state.changingProduct = state.products.find(
					(e) => e.id === action.payload
				);
			}
		},

		addProduct: (state, action) => {
			state.products = [...state.products, action.payload];
		},
	},
	extraReducers: (builder) => {
		builder
			.addCase(fetchProducts.pending, (state) => {
				state.status = "loading";
			})
			.addCase(fetchProducts.fulfilled, (state, action) => {
				console.log(action.payload);

				const adoptedData = action.payload.map((elem) => ({
					id: elem.id,
					name: elem.title,
					price: elem.price,
					paragraph: elem.description,
				}));

				state.data = adoptedData;
				state.status = "success";
			})
			.addCase(fetchProducts.rejected, (state, action) => {
				state.status = "failed";
				state.error = action.payload;
			});
	},
});

export const {
	setProducts,
	deleteProduct,
	changeProduct,
	updateChangingProduct,
	addProduct,
} = productSlice.actions;

export default productSlice.reducer;
