const { deleteAsync } = require('del')
const gulp = require('gulp')
const sass = require('gulp-sass')(require('sass')) // Compila o Sass
const concat = require('gulp-concat') // Junta os ficheiros
const cleanCSS = require('gulp-clean-css') // Minifica o CSS
const uglify = require('gulp-uglify')
const path = require('path')
const newer = require('gulp-newer')

var paths = {
    webroot: path.join(".", "wwwroot"),
    nodeModules: path.join(".", "node_modules"),
    css: path.join(".", "Styles"),
    js: path.join(".", "Scripts")
};

// A pasta raiz onde todas as libs vao parar
paths.destinationLibBase = path.join(paths.webroot, "lib")

// Pasta de raiz do bootstrap, fontawesome
paths.nodeModulesBootstrap = path.join(paths.nodeModules, "bootstrap")

//paths.nodeModulesFA = paths.nodeModules + "@fortawesome/fontawesome-free/"
paths.nodeModulesFA = path.join(paths.nodeModules, "@fortawesome", "fontawesome-free")

// Encontra todos os ficheiros .scss
paths.sassFiles = path.join(paths.css, "**", "*.scss")

// Encontra todos os ficheiros .js
paths.jsFiles = path.join(paths.js, "**", "*.js")

// Caminhos de origem
paths.bootstrapCss = path.join(paths.nodeModulesBootstrap, "dist", "css", "bootstrap.min.css")
paths.bootstrapJs = path.join(paths.nodeModulesBootstrap, "dist", "js", "bootstrap.min.js")
paths.jQuery = path.join(paths.nodeModules, "jquery", "dist", "jquery.min.js")
paths.popper = path.join(paths.nodeModules, "@popperjs", "core", "dist", "umd", "popper.min.js")
paths.jQueryValidation = path.join(paths.nodeModules, "jquery-validation", "dist", "jquery.validate.min.js")
paths.jQueryValidationUnobtrusive = path.join(paths.nodeModules, "jquery-validation-unobtrusive", "dist", "jquery.validate.unobtrusive.min.js")
paths.compiledCSSFileName = "main.min.css"
paths.compiledJSFile = "script.min.js"
paths.faCSS = path.join(paths.nodeModulesFA, "css", "all.min.css")
paths.faWebfonts = path.join(paths.nodeModulesFA, "webfonts", "*.*")

// Pastas de destino
paths.destinationBootstrapCssFolder = path.join(paths.destinationLibBase, "bootstrap", "css")
paths.destinationBootstrapJsFolder = path.join(paths.destinationLibBase, "bootstrap", "js")
paths.destinationJqueryFolder = path.join(paths.destinationLibBase, "jquery")
paths.destinationPopperJs = path.join(paths.destinationLibBase, "popper.js")
paths.destinationJqueryValidationFolder = path.join(paths.destinationLibBase, "jquery-validation")
paths.destinationjQueryValidationUnobtrusiveFolder = path.join(paths.destinationLibBase, "jquery-validation-unobtrusive")
paths.destinationCssFolder = path.join(paths.webroot, "css")
paths.destinationJSFolder = path.join(paths.webroot, "scripts")
paths.destinationFaCss = path.join(paths.destinationLibBase, "fontawesome", "css")
paths.destinationFaWebFonts = path.join(paths.destinationLibBase, "fontawesome", "webfonts")

/* função para limpar a pasta Lib*/
const clean = () => deleteAsync([paths.destinationLibBase, paths.destinationCssFolder, paths.destinationJSFolder])

// função para o bootstrap, jquery
const bootstrapCSS = () => gulp.src(paths.bootstrapCss).pipe(gulp.dest(paths.destinationBootstrapCssFolder))
const bootstrapJS = () => gulp.src(paths.bootstrapJs).pipe(gulp.dest(paths.destinationBootstrapJsFolder))
const jQuery = () => gulp.src(paths.jQuery).pipe(gulp.dest(paths.destinationJqueryFolder))
const popper = () => gulp.src(paths.popper).pipe(gulp.dest(paths.destinationPopperJs))
const jQueryValidation = () => gulp.src(paths.jQueryValidation).pipe(gulp.dest(paths.destinationJqueryValidationFolder))
const jQueryValidationUnobtrusive = () => gulp.src(paths.jQueryValidationUnobtrusive).pipe(gulp.dest(paths.destinationjQueryValidationUnobtrusiveFolder))
const fontAwesomeCSS = () => gulp.src(paths.faCSS).pipe(gulp.dest(paths.destinationFaCss))
const fontAwesomefonts = () => gulp.src(paths.faWebfonts, { buffer: false, encoding: false }).pipe(gulp.dest(paths.destinationFaWebFonts))

const compileSass = () => {
    console.log(`A compilar e minificar Sass para: ${paths.compiledCssFileName}`);

    return gulp.src(paths.sassFiles) // 1. Pega em todos os ficheiros SCSS
        .pipe(sass().on('error', sass.logError)) // 2. Compila SCSS para CSS
        .pipe(concat(paths.compiledCSSFileName)) // 3. Junta todos os CSS num único ficheiro (main.min.css)
        .pipe(cleanCSS({
            level: { 1: { specialComments: 0 } } // 4. Minifica o CSS resultante (remove espaços e comentários)
        }))
        .pipe(gulp.dest(paths.destinationCssFolder)); // 5. Grava em wwwroot/css/
}

const compiledJs = () => gulp.src(paths.jsFiles).pipe(concat(paths.compiledJSFile)).pipe(uglify()).pipe(gulp.dest(paths.destinationJSFolder))

// Monitoriza os ficheiros css e js
const watchFiles = () => { gulp.watch(paths.sassFiles, compileSass); gulp.watch(paths.jsFiles, compiledJs) }

// o gulp series executa as tarefas uma após outra em sequencia
// o gulp parellel executa as tarefas ao mesmo tempo
const build = gulp.series(
    clean,
    gulp.parallel(bootstrapCSS, bootstrapJS, jQuery, popper, jQueryValidation, jQueryValidationUnobtrusive, fontAwesomeCSS, fontAwesomefonts, compileSass, compiledJs)
)


exports.watchFiles = watchFiles

// Isto só executa a tarefa de limpar, por isso chamar o "gulp clean" no terminal
exports.clean = clean;

exports.cssMin = compileSass;

exports.jsMin = compiledJs;

exports.fontFonts = fontAwesomefonts

// Isto define a tarefa por padrão, basta só chamar o "gulp" no terminal
exports.default = gulp.series(build, watchFiles)
