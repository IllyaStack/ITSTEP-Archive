import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";

export const productApi = createApi({
	baseQuery: fetchBaseQuery({
		baseUrl: "https://fakestoreapi.com/",
	}),
	reducerPath: "products",
	endpoints: (build) => ({
		fetchProducts: build.query({
			query: () => ({ url: `/products` }),
		}),
		addProduct: build.mutation({
			query: (body) => ({ method: "post", url: `/products`, body }),
		}),
	}),
});

export const { useFetchProductsQuery, useAddProductMutation } = productApi;
