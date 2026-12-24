import js from '@eslint/js';
import { defineConfig, globalIgnores } from 'eslint/config';
import prettier from 'eslint-config-prettier/flat';
import hooks from 'eslint-plugin-react-hooks';
import globals from 'globals';
import ts from 'typescript-eslint';

const lines = (max) => ['warn', { max, skipBlankLines: true, skipComments: true }];

export default defineConfig(
  globalIgnores(['dist/**', 'coverage/**', '**/*.generated.*']),
  {
    files: ['**/*.js'],
    extends: [js.configs.recommended],
    languageOptions: { globals: globals.node },
  },
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      js.configs.recommended,
      ts.configs.recommendedTypeChecked,
      hooks.configs.flat.recommended,
    ],
    languageOptions: {
      parserOptions: { projectService: true, tsconfigRootDir: import.meta.dirname },
    },
    linterOptions: { reportUnusedDisableDirectives: 'error' },
    rules: {
      '@typescript-eslint/consistent-type-imports': 'error',
      '@typescript-eslint/no-explicit-any': 'error',
      '@typescript-eslint/no-floating-promises': 'error',
      '@typescript-eslint/no-unused-vars': 'error',
      'react-hooks/exhaustive-deps': 'error',
      eqeqeq: ['error', 'always'],
      'no-console': 'error',
      'no-debugger': 'error',
      'no-duplicate-imports': ['error', { allowSeparateTypeImports: true }],
      'prefer-const': 'error',
      complexity: ['warn', 10],
      'max-depth': ['warn', 3],
      'max-params': ['warn', 4],
      'max-lines': lines(150),
      'max-lines-per-function': [
        'warn',
        { max: 30, skipBlankLines: true, skipComments: true, IIFEs: true },
      ],
    },
  },
  { files: ['**/*.tsx'], rules: { 'max-lines-per-function': lines(100) } },
  { files: ['**/pages/*.tsx'], rules: { 'max-lines': lines(200) } },
  { files: ['**/{hooks,validation}/*.ts'], rules: { 'max-lines': lines(120) } },
  { files: ['**/utils/*.ts'], rules: { 'max-lines': lines(100) } },
  { files: ['**/*.{test,spec}.{ts,tsx}'], rules: { 'max-lines': lines(300) } },
  prettier,
);
