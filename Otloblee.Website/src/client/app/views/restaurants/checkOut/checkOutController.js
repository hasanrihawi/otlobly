(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('checkOutController', checkOutController);

    checkOutController.$inject = ['restaurantsService', 'auth','$state'];
    function checkOutController(restaurantsService, auth,$state) {
        var vm = this;
        vm.bill = restaurantsService.bill.get();
        vm.sentOrder = submit;
        activate();
        vm.payment ={};
        vm.payment.paymentType = 'Cash';

        ////////////////

        function activate() {
            if(!restaurantsService.bill.isVar())
                $state.go('restaurants');
        }

        function submit(order) {
            var newOrder = {
                paymentType: order.paymentType,
                deliveryAddress: vm.bill.userInfo.fullAddress,
                userNotes: vm.bill.userInfo.userNotes,
                userId: auth.user.id,
                firstName: vm.bill.userInfo.firstName,
                lastName: vm.bill.userInfo.lastName,
                phoneNumber: vm.bill.userInfo.phoneNumber,
                fullAddress: vm.bill.userInfo.fullAddress,
                restaurantId: vm.bill.restaurantId,
                orderDetails: vm.bill.orders
            }


            restaurantsService.submitOrder(newOrder).then(function (result) {
                vm.bill.createdDateTime  = result.result.createdDateTime;
                restaurantsService.bill.set(vm.bill);
                $state.go('restaurants.orderHasSent');
            });
        }
    }
})();