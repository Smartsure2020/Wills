module.exports = {
    corePlugins: {
        preflight: false,
    },
    mode: 'jit',
    content: ["./**/*.{html,razor}"],
    theme: {
        extend: {},
    },
    plugins: [require("daisyui")],
}