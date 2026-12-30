using Bookstore.Application.DTOs;
using Bookstore.Application.Services;
using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Bookstore.Tests;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _repoMock = new();
    private readonly BookService _service;

    public BookServiceTests()
    {
        _service = new BookService(_repoMock.Object, NullLogger<BookService>.Instance);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateBook_WhenNotDuplicated()
    {
        _repoMock.Setup(r => r.ExistsDuplicateAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new CreateBookRequest(
            "Clean Code", "Robert C. Martin", "9780132350884",
            "Engenharia", "Prentice Hall", 2008, 120.00m, 5);

        var result = await _service.CreateAsync(request);

        Assert.Equal("Clean Code", result.Title);
        Assert.Equal("9780132350884", result.Isbn);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowDuplicateException_WhenBookAlreadyExists()
    {
        _repoMock.Setup(r => r.ExistsDuplicateAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new CreateBookRequest(
            "Clean Code", "Robert C. Martin", "9780132350884",
            "Engenharia", "Prentice Hall", 2008, 120.00m, 5);

        await Assert.ThrowsAsync<DuplicateBookException>(() => _service.CreateAsync(request));
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFound_WhenBookDoesNotExist()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Book?)null);

        await Assert.ThrowsAsync<BookNotFoundException>(() => _service.GetByIdAsync(id));
    }

    [Fact]
    public async Task UpdateAsync_ShouldPassOwnIdAsExcludeId_AndUpdateBook()
    {
        var existing = new Book("Codigo Limpo", "Robert C. Martin", "9788576082675", "Engenharia", "Alta Books", 2009, 90.00m, 3);
        _repoMock.Setup(r => r.GetByIdAsync(existing.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _repoMock.Setup(r => r.ExistsDuplicateAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), existing.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new UpdateBookRequest(
            "Codigo Limpo", "Robert C. Martin", "9788576082675",
            "Engenharia", "Alta Books", 2009, 99.90m, 10);

        var updated = await _service.UpdateAsync(existing.Id, request);

        Assert.Equal(99.90m, updated.Price);
        Assert.Equal(10, updated.StockQuantity);
        _repoMock.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowDuplicateException_WhenConflictsWithAnotherBook()
    {
        var existing = new Book("Livro A", "Autor A", "1111111111", "Geral", "Editora", 2020, 50m, 2);
        _repoMock.Setup(r => r.GetByIdAsync(existing.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _repoMock.Setup(r => r.ExistsDuplicateAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), existing.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new UpdateBookRequest("Livro B", "Autor B", "2222222222", "Geral", "Editora", 2020, 50m, 2);

        await Assert.ThrowsAsync<DuplicateBookException>(() => _service.UpdateAsync(existing.Id, request));
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveBook_WhenExists()
    {
        var existing = new Book("Dom Casmurro", "Machado de Assis", "9788520939109", "Literatura", "Nova Fronteira", 1899, 39.90m, 5);
        _repoMock.Setup(r => r.GetByIdAsync(existing.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        await _service.DeleteAsync(existing.Id);

        _repoMock.Verify(r => r.DeleteAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ShouldNormalizeInvalidPaginationValues()
    {
        _repoMock.Setup(r => r.GetAllAsync(null, null, null, null, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Book>(), 0));

        var result = await _service.GetAllAsync(new BookQueryParams(Page: -3, PageSize: 500));

        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
    }
}
