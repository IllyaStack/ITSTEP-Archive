const PaymentApp = artifacts.require('PaymentApp');
module.exports = function (deployer) {
    deployer.deploy(PaymentApp);
};