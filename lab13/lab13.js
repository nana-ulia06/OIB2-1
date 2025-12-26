const crypto = require("crypto");

// Создание хэша SHA-512
const hash = crypto.createHash("sha512").update("ВашаФамилия").digest("hex");
console.log("Хэш (SHA-512):", hash);

// Генерация ключей RSA
const { publicKey, privateKey } = crypto.generateKeyPairSync("rsa", {
  modulusLength: 2048,
});

// Шифрование RSA-OAEP
const encryptedData = crypto.publicEncrypt(
  {
    key: publicKey,
    padding: crypto.constants.RSA_PKCS1_OAEP_PADDING,
    oaepHash: "sha256",
  },
  Buffer.from("ВашаФамилия")
);

console.log("Зашифрованные данные (RSA-OAEP):", encryptedData.toString("base64"));

// Дешифрование RSA-OAEP
const decryptedData = crypto.privateDecrypt(
  {
    key: privateKey,
    padding: crypto.constants.RSA_PKCS1_OAEP_PADDING,
    oaepHash: "sha256",
  },
  encryptedData
);

console.log("Расшифрованные данные (RSA-OAEP):", decryptedData.toString());

const aesKeyWrap = require("node-aes-keywrap");

const keyToWrap = crypto.randomBytes(16); // Генерация ключа для упаковки
const wrappingKey = crypto.randomBytes(16); // AES ключ

const wrappedKey = aesKeyWrap.wrapKey(wrappingKey, keyToWrap);
console.log("Упакованный ключ (AES-KW):", wrappedKey.toString("hex"));

const unwrappedKey = aesKeyWrap.unwrapKey(wrappingKey, wrappedKey);
console.log("Распакованный ключ (AES-KW):", unwrappedKey.toString("hex"));

const sign = crypto.createSign("RSA-SHA256");
sign.update("Сообщение");
const signature = sign.sign(privateKey, "hex");
console.log("Подпись сообщения (RSA-PSS):", signature);

const verify = crypto.createVerify("RSA-SHA256");
verify.update("Сообщение");
const isValid = verify.verify(publicKey, signature, "hex");
console.log("Подлинность подписи:", isValid);