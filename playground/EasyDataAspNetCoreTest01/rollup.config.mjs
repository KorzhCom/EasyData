import {nodeResolve} from '@rollup/plugin-node-resolve'
import commonjs from '@rollup/plugin-commonjs'
import terser from '@rollup/plugin-terser'
import postcss from 'rollup-plugin-postcss'
import autoprefixer from "autoprefixer"
import progress from 'rollup-plugin-progress'
import typescript from '@rollup/plugin-typescript'
// import typedoc from '@olton/rollup-plugin-typedoc'
import noEmit from 'rollup-plugin-no-emit'
import multi from '@rollup/plugin-multi-entry'
import * as path from "path";
import * as fs from "fs";
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

// The skin stylesheets, under the names applySkin() asks for: wwwroot/css/skins/easydata.skin.<id>.css
const copySkins = () => ({
    name: 'copy-skins',
    writeBundle() {
        const from = path.resolve(__dirname, 'node_modules/@easydata/ui/dist/assets/css/skins');
        const src = fs.existsSync(from) ? from : path.resolve(__dirname, '../../node_modules/@easydata/ui/dist/assets/css/skins');
        const to = path.resolve(__dirname, 'wwwroot/css/skins');
        fs.mkdirSync(to, { recursive: true });
        for (const file of fs.readdirSync(src).filter(f => f.endsWith('.css'))) {
            fs.copyFileSync(path.join(src, file), path.join(to, `easydata.skin.${file}`));
        }
    }
})

const production = !(process.env.ROLLUP_WATCH),
    sourcemap = !production

const banner = `
/*!
 * EasyData.JS Demo
 * Copyright ${new Date().getFullYear()} Korzh.com
 * Licensed under MIT
 !*/
`

export default [
    {
        input: ['./ts/styles.js', './ts/easydata.ts'],
        watch: {
            clearScreen: false
        },
        plugins: [
            progress({ clearLine: true, }),
            multi(),
            typescript({sourceMap: sourcemap, declaration: false, }),
            nodeResolve({
            }),
            commonjs(),
            postcss({
                extract: false,
                // A skin's stylesheet must come after easydata.css. The layout writes the saved
                // skin's <link data-ed-skin-css> into <head> before this bundle runs, so the
                // bundled CSS goes in front of it; without a skin it is appended as usual.
                inject: cssVariableName => `(function (css) {
                    if (typeof document === 'undefined') return;
                    var style = document.createElement('style');
                    style.appendChild(document.createTextNode(css));
                    document.head.insertBefore(style, document.head.querySelector('link[data-ed-skin-css]'));
                })(${cssVariableName});`,
                minimize: true,
                use: ['less'],
                sourceMap: sourcemap,
                plugins: [
                    autoprefixer(),
                ]
            }),
            copySkins(),
        ],
        output: [
            {
                file: './wwwroot/js/easydata-all.js',
                format: 'iife',
                name: 'easydata',
                sourcemap,
                banner,
                plugins: [
                ]
            },
            {
                file: './wwwroot/js/easydata-all.min.js',
                format: 'iife',
                name: 'easydata',
                sourcemap,
                banner,
                plugins: [
                    terser()
                ]
            },
        ]
    },
];