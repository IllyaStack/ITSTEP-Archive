import os
import motor.motor_asyncio
from fastapi import FastAPI, Depends, HTTPException, status
from pydantic import BaseModel, Field
from typing import List, Optional
from bson import ObjectId
from fastapi.middleware.cors import CORSMiddleware

#MongoDB setup
#MONGO_DETAILS = os.getenv("MONGO_URL", "mongodb+srv://tmxfsd:zdTmjJCGYjxDkbb0@cluster1.ziyl7g4.mongodb.net/db1?retryWrites=true&w=majority&appName=Cluster1")
MONGO_DETAILS = os.getenv("MONGO_URL", "mongodb+srv://tmxfsd:<db_password>@cluster1.efsqcbu.mongodb.net/db1?retryWrites=true&w=majority&appName=Cluster1")
client = motor.motor_asyncio.AsyncIOMOtorClient(MONGO_DETAILS)
database = client.contacts_db
contacts_collection = database.get_collection("contacts")

#Pydantic Models for Request/Response
class PyObjectId(ObjectId):
    pass

class ContactBase(BaseModel):
    name: str
    email: str
    phone: str

class ContactCreate(ContactBase):
    pass 

class ContactInDB(ContactBase):
    id: PyObjectId = Field(default_factory=PyObjectId, alias="_id")

app = FastAPI()


origins = [
    'http://localhost:5173/',
    'http://127.0.0.1:5173/',
]


app.add_middleware(
    CORSMiddleware,
    allow_origins=origins,
    allow_credentials=True,
    allow_methods=['*'],
    allow_headers=['*'],
)

@app.post('/contacts/', response_model=ContactInDB, status_code=status.HTTP_201_CREATED)
async def create_contact(contact: ContactCreate):
    contact_dict = contact.dict()
    result = await contacts_collection.insert_one(contact_dict)
    new_contact = await contacts_collection.find_one({'_id': result.inserted_id})
    return new_contact


@app.get('/contacts/', response_model=List[ContactInDB])
async def read_contacts(_skip: int = 0, _limit: int = 10):
    contacts = []
    async for contact in contacts_collection.find().skip(_skip).limit(_limit):
        contacts.append(ContactInDB(**contact))
    return contacts


@app.put('/contacts/{contact_id}', response_model=ContactInDB)
async def update_contact(contact_id: str, contact: ContactCreate):
    if not ObjectId.is_valid(contact_id):
        raise HTTPException(status_code=400, detail='Invalid ContactId')

    update_result = await contacts_collection.update_one(
        {'_id' : ObjectId(contact_id)}, {'$set': contact.dict()}
    )
    if update_result.modified_count == 1:
        update_contact = await contacts_collection.find_one({'_id': ObjectId(contact_id)})
        return ContactInDB(**updated_contact)
    raise HTTPException(status_code=404, detail='Updatet Contact Not Found')


@app.delete('/contacts/{contact_id}', status_code=status.HTTP_204_NO_CONTENT)
async def delete_contact(contact_id: str):
    if not ObjectId.is_valid(contact_id):
        raise HTTPException(status_code=400, detail='Invalid ContactId')

    delete_result = await contacts_collection.delete_one(
        {'_id' : ObjectId(contact_id)}
    )
    if delete_result.modified_count == 1:
        return{'message': 'Contact deleted successfully'}
    raise HTTPException(status_code=404, detail='Deleting contact was failed')