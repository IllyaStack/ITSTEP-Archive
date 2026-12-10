export const selectModalisShowByType = (type) => (state) =>
	state.modals.list[type].isShow;
