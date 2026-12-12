CREATE TYPE card_rarity AS ENUM ('C', 'UC', 'R', 'SR', 'SEC', 'L', 'SP', 'TR', 'P');
CREATE TYPE card_type AS ENUM ('Leader', 'Character', 'Stage', 'Event', 'Don');
CREATE TYPE card_color AS ENUM ('Red', 'Green', 'Blue', 'Purple', 'Black', 'Yellow', 'Multi');

CREATE TABLE series (
                        id SERIAL PRIMARY KEY,
                        code VARCHAR(20) UNIQUE NOT NULL,
                        name VARCHAR(200) NOT NULL,
                        total_cards INTEGER DEFAULT 0,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE card (
                      id SERIAL PRIMARY KEY,
                      card_number VARCHAR(20) UNIQUE NOT NULL,
                      name VARCHAR(200) NOT NULL,
                      card_type card_type NOT NULL,
                      color card_color,
                      rarity card_rarity,
                      life INTEGER,
                      cost INTEGER,
                      power INTEGER,
                      counter INTEGER,
                      attribute VARCHAR(50),
                      traits TEXT,
                      effect TEXT,
                      block_icon INTEGER,
                      image_url VARCHAR(500),
                      series_id INTEGER REFERENCES series(id),
                      created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE users (
                       id SERIAL PRIMARY KEY,
                       username VARCHAR(100) UNIQUE NOT NULL,
                       email VARCHAR(200) UNIQUE NOT NULL,
                       password_hash VARCHAR(500) NOT NULL,
                       created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE review (
                        id SERIAL PRIMARY KEY,
                        card_id INTEGER NOT NULL REFERENCES card(id) ON DELETE CASCADE,
                        user_name VARCHAR(100) NOT NULL,
                        text TEXT NOT NULL,
                        rating INTEGER CHECK (rating >= 1 AND rating <= 5),
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_card_number ON card(card_number);
CREATE INDEX idx_card_name ON card(name);
CREATE INDEX idx_card_type ON card(card_type);
CREATE INDEX idx_card_color ON card(color);
CREATE INDEX idx_card_rarity ON card(rarity);
CREATE INDEX idx_card_series ON card(series_id);
CREATE INDEX idx_review_card ON review(card_id);

INSERT INTO series (code, name, total_cards)
VALUES ('OP-17', 'THE WORLD''S STRONGEST WARRIORS', 169);