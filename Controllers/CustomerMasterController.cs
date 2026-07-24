using ERP.API.Data;
using ERP.API.DTOs;
using ERP.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerMasterController : ControllerBase
    {
        private readonly ERPDbContext _context;

        public CustomerMasterController(ERPDbContext context)
        {
            _context = context;
        }

        // GET: api/CustomerMaster/dropdowns
        // Returns Location and State option lists for the Add/Edit form.
        // NOTE: assumes StateMasters and LocationMasters DbSets exist on ERPDbContext
        // (adjust names/fields to match your actual models).
        [HttpGet("dropdowns")]
        public async Task<IActionResult> GetDropdowns()
        {
            var states = await _context.StateMasters
                .Where(s => s.DISPSTATUS == 1)
                .Select(s => new { id = s.STATEID, name = s.STATENAME })
                .ToListAsync();

            var locations = await _context.LocationMasters
                .Where(l => l.DISPSTATUS == 1)
                .Select(l => new { id = l.LOCTID, name = l.LOCTNAME, stateid = l.STATEID })
                .ToListAsync();

            return Ok(new { states, locations });
        }

        // GET: api/CustomerMaster/list
        [HttpGet("list")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await (
                from c in _context.CustomerMasters
                join l in _context.LocationMasters on c.LOCTID equals l.LOCTID into locJoin
                from l in locJoin.DefaultIfEmpty()
                join s in _context.StateMasters on c.STATEID equals s.STATEID into stateJoin
                from s in stateJoin.DefaultIfEmpty()
                select new CustomerMasterDto
                {
                    CATEID = c.CATEID,
                    CATENAME = c.CATENAME,
                    CATEDNAME = c.CATEDNAME,
                    CATEADDR1 = c.CATEADDR1,
                    CATEADDR2 = c.CATEADDR2,
                    CATEADDR3 = c.CATEADDR3,
                    CATEADDR4 = c.CATEADDR4,
                    CATEADDR5 = c.CATEADDR5,
                    LOCTID = c.LOCTID,
                    LocationName = l != null ? l.LOCTNAME : null,
                    STATEID = c.STATEID,
                    StateName = s != null ? s.STATENAME : null,
                    CATEPHN1 = c.CATEPHN1,
                    CATEPHN2 = c.CATEPHN2,
                    CATEPHN3 = c.CATEPHN3,
                    CATEPHN4 = c.CATEPHN4,
                    CATEPNAME = c.CATEPNAME,
                    CATEMAIL = c.CATEMAIL,
                    CATE_GST_NO = c.CATE_GST_NO,
                    CATE_PAN_NO = c.CATE_PAN_NO,
                    CATE_TAN_NO = c.CATE_TAN_NO,
                    CATE_PEST_LIC_NO = c.CATE_PEST_LIC_NO,
                    CATE_SEED_LIC_NO = c.CATE_SEED_LIC_NO,
                    CATECODE = c.CATECODE,
                    CATE_CRDTPRD = c.CATE_CRDTPRD,
                    CATE_BANK_NAME = c.CATE_BANK_NAME,
                    CATE_BRNCH_NAME = c.CATE_BRNCH_NAME,
                    CATE_IFSC_CODE = c.CATE_IFSC_CODE,
                    CATE_ACNO = c.CATE_ACNO,
                    CATE_IBAN_CODE = c.CATE_IBAN_CODE,
                    CATE_SWIFT_CODE = c.CATE_SWIFT_CODE,
                    CATE_DSGNDESC = c.CATE_DSGNDESC,
                    DISPSTATUS = c.DISPSTATUS
                }).ToListAsync();

            return Ok(customers);
        }

        // GET: api/CustomerMaster/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var c = await _context.CustomerMasters.FindAsync(id);
            if (c == null) return NotFound();

            return Ok(new CustomerMasterDto
            {
                CATEID = c.CATEID,
                CATENAME = c.CATENAME,
                CATEDNAME = c.CATEDNAME,
                CATEADDR1 = c.CATEADDR1,
                CATEADDR2 = c.CATEADDR2,
                CATEADDR3 = c.CATEADDR3,
                CATEADDR4 = c.CATEADDR4,
                CATEADDR5 = c.CATEADDR5,
                LOCTID = c.LOCTID,
                STATEID = c.STATEID,
                CATEPHN1 = c.CATEPHN1,
                CATEPHN2 = c.CATEPHN2,
                CATEPHN3 = c.CATEPHN3,
                CATEPHN4 = c.CATEPHN4,
                CATEPNAME = c.CATEPNAME,
                CATEMAIL = c.CATEMAIL,
                CATE_GST_NO = c.CATE_GST_NO,
                CATE_PAN_NO = c.CATE_PAN_NO,
                CATE_TAN_NO = c.CATE_TAN_NO,
                CATE_PEST_LIC_NO = c.CATE_PEST_LIC_NO,
                CATE_SEED_LIC_NO = c.CATE_SEED_LIC_NO,
                CATECODE = c.CATECODE,
                CATE_CRDTPRD = c.CATE_CRDTPRD,
                CATE_BANK_NAME = c.CATE_BANK_NAME,
                CATE_BRNCH_NAME = c.CATE_BRNCH_NAME,
                CATE_IFSC_CODE = c.CATE_IFSC_CODE,
                CATE_ACNO = c.CATE_ACNO,
                CATE_IBAN_CODE = c.CATE_IBAN_CODE,
                CATE_SWIFT_CODE = c.CATE_SWIFT_CODE,
                CATE_DSGNDESC = c.CATE_DSGNDESC,
                DISPSTATUS = c.DISPSTATUS
            });
        }

        // POST: api/CustomerMaster/create
        [HttpPost("create")]
        public async Task<IActionResult> CreateCustomer(CustomerMasterDto dto)
        {
            var customer = new CustomerMaster
            {
                CATENAME = dto.CATENAME,
                CATEDNAME = dto.CATEDNAME,
                CATEADDR1 = dto.CATEADDR1,
                CATEADDR2 = dto.CATEADDR2,
                CATEADDR3 = dto.CATEADDR3,
                CATEADDR4 = dto.CATEADDR4,
                CATEADDR5 = dto.CATEADDR5,
                LOCTID = dto.LOCTID,
                STATEID = dto.STATEID,
                CATEPHN1 = dto.CATEPHN1,
                CATEPHN2 = dto.CATEPHN2,
                CATEPHN3 = dto.CATEPHN3,
                CATEPHN4 = dto.CATEPHN4,
                CATEPNAME = dto.CATEPNAME,
                CATEMAIL = dto.CATEMAIL,
                CATE_GST_NO = dto.CATE_GST_NO,
                CATE_PAN_NO = dto.CATE_PAN_NO,
                CATE_TAN_NO = dto.CATE_TAN_NO,
                CATE_PEST_LIC_NO = dto.CATE_PEST_LIC_NO,
                CATE_SEED_LIC_NO = dto.CATE_SEED_LIC_NO,
                CATECODE = dto.CATECODE,
                CATE_CRDTPRD = dto.CATE_CRDTPRD,
                CATE_BANK_NAME = dto.CATE_BANK_NAME,
                CATE_BRNCH_NAME = dto.CATE_BRNCH_NAME,
                CATE_IFSC_CODE = dto.CATE_IFSC_CODE,
                CATE_ACNO = dto.CATE_ACNO,
                CATE_IBAN_CODE = dto.CATE_IBAN_CODE,
                CATE_SWIFT_CODE = dto.CATE_SWIFT_CODE,
                CATE_DSGNDESC = dto.CATE_DSGNDESC,
                DISPSTATUS = dto.DISPSTATUS,

                // System-managed fields, set automatically (not from frontend)
                CUSRID = "admin",           // TODO: replace with actual logged-in username later
                LMUSRID = 0,
                PRCSDATE = DateTime.Now,
                CATENO = 1,
                CATESTYPE = 0,
                CATETID = 2, // TODO: not currently a form field; hardcoded system default
                ACHEADID = 1
            };

            _context.CustomerMasters.Add(customer);
            await _context.SaveChangesAsync();

            return Ok(new { status = true, message = "Customer Created Successfully" });
        }

        // PUT: api/CustomerMaster/update/5
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, CustomerMasterDto dto)
        {
            var customer = await _context.CustomerMasters.FindAsync(id);
            if (customer == null) return NotFound();

            customer.CATENAME = dto.CATENAME;
            customer.CATEDNAME = dto.CATEDNAME;
            customer.CATEADDR1 = dto.CATEADDR1;
            customer.CATEADDR2 = dto.CATEADDR2;
            customer.CATEADDR3 = dto.CATEADDR3;
            customer.CATEADDR4 = dto.CATEADDR4;
            customer.CATEADDR5 = dto.CATEADDR5;
            customer.LOCTID = dto.LOCTID;
            customer.STATEID = dto.STATEID;
            customer.CATEPHN1 = dto.CATEPHN1;
            customer.CATEPHN2 = dto.CATEPHN2;
            customer.CATEPHN3 = dto.CATEPHN3;
            customer.CATEPHN4 = dto.CATEPHN4;
            customer.CATEPNAME = dto.CATEPNAME;
            customer.CATEMAIL = dto.CATEMAIL;
            customer.CATE_GST_NO = dto.CATE_GST_NO;
            customer.CATE_PAN_NO = dto.CATE_PAN_NO;
            customer.CATE_TAN_NO = dto.CATE_TAN_NO;
            customer.CATE_PEST_LIC_NO = dto.CATE_PEST_LIC_NO;
            customer.CATE_SEED_LIC_NO = dto.CATE_SEED_LIC_NO;
            customer.CATECODE = dto.CATECODE;
            customer.CATE_CRDTPRD = dto.CATE_CRDTPRD;
            customer.CATE_BANK_NAME = dto.CATE_BANK_NAME;
            customer.CATE_BRNCH_NAME = dto.CATE_BRNCH_NAME;
            customer.CATE_IFSC_CODE = dto.CATE_IFSC_CODE;
            customer.CATE_ACNO = dto.CATE_ACNO;
            customer.CATE_IBAN_CODE = dto.CATE_IBAN_CODE;
            customer.CATE_SWIFT_CODE = dto.CATE_SWIFT_CODE;
            customer.CATE_DSGNDESC = dto.CATE_DSGNDESC;
            customer.DISPSTATUS = dto.DISPSTATUS;
            customer.LMUSRID = 0; // TODO: replace with actual logged-in userId later

            await _context.SaveChangesAsync();

            return Ok(new { status = true, message = "Customer Updated Successfully" });
        }

        // DELETE: api/CustomerMaster/delete/5
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.CustomerMasters.FindAsync(id);
            if (customer == null) return NotFound();

            _context.CustomerMasters.Remove(customer);
            await _context.SaveChangesAsync();

            return Ok(new { status = true, message = "Customer Deleted Successfully" });
        }
    }
}