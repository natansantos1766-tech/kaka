# blockchain_minimo.py
import hashlib, json, time
from typing import List, Dict
from dataclasses import dataclass, field

@dataclass
class Transaction:
    sender: str
    recipient: str
    amount: float

@dataclass
class Block:
    index: int
    timestamp: float
    transactions: List[Transaction]
    previous_hash: str
    nonce: int = 0
    def compute_hash(self):
        block_string = json.dumps({
            "index": self.index,
            "timestamp": self.timestamp,
            "transactions": [t.__dict__ for t in self.transactions],
            "previous_hash": self.previous_hash,
            "nonce": self.nonce
        }, sort_keys=True)
        return hashlib.sha256(block_string.encode()).hexdigest()

class SimpleChain:
    def __init__(self, difficulty=3):
        self.unconfirmed_tx: List[Transaction] = []
        self.chain: List[Block] = []
        self.difficulty = difficulty
        self.create_genesis()

    def create_genesis(self):
        genesis = Block(0, time.time(), [], "0")
        genesis_hash = self.proof_of_work(genesis)
        self.chain.append(genesis)

    def last_block(self):
        return self.chain[-1]

    def add_transaction(self, sender, recipient, amount):
        self.unconfirmed_tx.append(Transaction(sender, recipient, amount))

    def proof_of_work(self, block: Block):
        block.nonce = 0
        computed_hash = block.compute_hash()
        target = '0' * self.difficulty
        while not computed_hash.startswith(target):
            block.nonce += 1
            computed_hash = block.compute_hash()
        return computed_hash

    def mine(self, miner_address):
        if not self.unconfirmed_tx:
            return False
        new_block = Block(index=self.last_block().index + 1,
                          timestamp=time.time(),
                          transactions=self.unconfirmed_tx.copy(),
                          previous_hash=self.last_block().compute_hash())
        proof = self.proof_of_work(new_block)
        self.chain.append(new_block)
        # recompensa de mineração: adiciona transação para o minerador
        self.unconfirmed_tx = [Transaction("NETWORK_REWARD", miner_address, 1.0)]
        return new_block.index

# Uso
if __name__ == "__main__":
    c = SimpleChain(difficulty=4)
    c.add_transaction("alice", "bob", 5)
    c.add_transaction("bob", "charlie", 2)
    print("Minerando bloco...")
    c.mine("miner1")
    for b in c.chain:
        print("Index:", b.index, "Txs:", [t.__dict__ for t in b.transactions])
