using CleanArchitecture.Domain.Abstractions;
﻿using AutoMapper;
using CleanArchitecture.Application.Features.CarFeatures.Commands.CreateCar;
using CleanArchitecture.Application.Features.CarFeatures.Queries.GetAllCar;
using CleanArchitecture.Application.Services;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Repositories;
using CleanArchitecture.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using X.PagedList.EF;

namespace CleanArchitecture.Persistence.Services;

public sealed class CarService : ICarService
{
    private readonly AppDbContext _context;
    private readonly ICarRepository _carRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CarService(AppDbContext context, IMapper mapper, ICarRepository carRepository, IUnitOfWork unitOfWork)
    {
        _context = context;
        _mapper = mapper;
        _carRepository = carRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(CreateCarCommand request, CancellationToken cancellationToken)
    {        
        Car car = _mapper.Map<Car>(request);

        //await _context.Set<Car>().AddAsync(car, cancellationToken);
        //await _context.SaveChangesAsync(cancellationToken);

        await _carRepository.AddAsync(car, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

   public async Task<PaginationResult<Car>> GetAllAsync(GetAllCarQuery request, CancellationToken cancellationToken)
{
    var pagedList = 
        await _carRepository
        .GetWhere(p => p.Name.ToLower().Contains(request.Search.ToLower()))     
        .OrderBy(p => p.Name)
        .ToPagedListAsync(request.PageNumber, request.PageSize, null, cancellationToken);

    PaginationResult<Car> cars = new PaginationResult<Car>
    {
        Items = pagedList.ToList(),
        PageNumber = pagedList.PageNumber,
        PageSize = pagedList.PageSize,
        TotalPages = pagedList.PageCount,
        TotalRecords = pagedList.TotalItemCount
    };
    return cars;
}
}
