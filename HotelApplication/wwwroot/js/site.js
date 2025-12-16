// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification


$(document).ready(function () {
    $('.btn-toggle-password').on('click', function () {
        let input = $(this).closest('.input-group').find('input');
        let icon = $(this).find('i');

        if (input.attr('type') === 'password') {
            input.attr('type', 'text');
            icon.removeClass('fa-eye').addClass('fa-eye-slash');
        } else {
            input.attr('type', 'password');
            icon.removeClass('fa-eye-slash').addClass('fa-eye');
        }
    });
});
