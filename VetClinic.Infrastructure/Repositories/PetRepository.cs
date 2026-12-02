using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class PetRepository : IPetRepository
{
    private readonly VetClinicDbContext _context;

    public PetRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Pet>> GetAllAsync()
        => await _context.Pets.Include(p => p.Owner).ToListAsync();

    public async Task<IEnumerable<Pet>> GetByOwnerIdAsync(int ownerId)
        => await _context.Pets
            .Where(p => p.OwnerId == ownerId && p.IsActive)
            .ToListAsync();

    public async Task<Pet?> GetByIdAsync(int id)
        => await _context.Pets
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pet?> GetByNameAndOwnerIdAsync(string name, int ownerId)
        => await _context.Pets
            .Where(p => p.Name == name && p.OwnerId == ownerId && p.IsActive)
            .FirstOrDefaultAsync();

    public async Task<Pet?> GetWithVaccinesAsync(int id)
        => await _context.Pets
            .Include(p => p.Owner)
            .Include(p => p.VaccineRecords.OrderByDescending(v => v.AdministeredDate))
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pet?> GetWithAppointmentsAsync(int id)
        => await _context.Pets
            .Include(p => p.Owner)
            .Include(p => p.Appointments.OrderByDescending(a => a.StartDateTime))
                .ThenInclude(a => a.Veterinarian)
                    .ThenInclude(v => v.User)
            .Include(p => p.Appointments)
                .ThenInclude(a => a.Service)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pet> AddAsync(Pet pet)
    {
        await _context.Pets.AddAsync(pet);
        return pet;
    }

    public void Update(Pet pet)
        => _context.Pets.Update(pet);

    public void Delete(Pet pet)
        => pet.IsActive = false;
}