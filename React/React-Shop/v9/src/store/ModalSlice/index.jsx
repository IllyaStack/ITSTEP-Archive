import { createSlice } from "@reduxjs/toolkit";

const initialState = {
	list: {
		add: { isShow: false },
		edit: { isShow: false },
		cart: { isShow: false },
	},
};

export const modalSlice = createSlice({
	name: "modals",
	initialState,
	reducers: {
		changeIsShow: (state, action) => {
			state.list = {
				...state.list,
				[action.payload.type]: { isShow: action.payload.isShow },
			};
		},
	},
});

export const { changeIsShow } = modalSlice.actions;

export default modalSlice.reducer;
