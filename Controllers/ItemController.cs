using Item_Inventory.InventoryObject;
using Item_Inventory.InventoryService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Security.Principal;

namespace ItemInventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly ItemService service;

        public ItemController()
        {
            service = new ItemService();
        }


        [HttpPost]
        public ActionResult<Item> CreateItem([FromBody] Item item)
        {
            if (item == null)
            {
                return BadRequest("Item data is required.");
            }

            var newItem = new Item(item.name, item.amount);

            var created = service.create(item);

            if (!created)
            {
                return Conflict("Item could not be created.");
            }

            return CreatedAtAction(
                nameof(GetItem),
                new { name = item.name },
                newItem);
        }

        [HttpDelete("{name}")]
        public ActionResult<Item> DeleteItem(string name)
        {
            var itemExist = service.exist(name);

            if (!itemExist)
            {
                return NotFound();
            }

            service.delete(new Item(name, 0));

            return NoContent();
        }

        [HttpPatch("{name}/add")]
        public IActionResult AddAmount(string name, [FromBody] int amount)
        {
            var itemExist = service.exist(name);

            if (!itemExist)
            {
                return NotFound();
            }

            Item newItem = new Item(name, 0);
            service.add(newItem, amount);
            return NoContent();
        }

        [HttpPatch("{name}/remove")]
        public IActionResult RemoveAmmount(string name, [FromBody] int amount)
        {
            var itemExist = service.exist(name);

            if (!itemExist)
            {
                return NotFound();
            }

            Item newItem = new Item(name, 0);
            service.remove(newItem, amount);
            return NoContent();
        }

        [HttpGet("{name}")]
        public ActionResult<Item> GetItem(string name)
        {
            var item = service.search(name);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }
    }
}
