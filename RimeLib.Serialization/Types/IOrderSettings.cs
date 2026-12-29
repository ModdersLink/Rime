///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// OrderSettings, declared in MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, Venice.<br/>
	/// </remarks>
	public interface IOrderSettings :
		IAsset
	{
		/// <summary>
		/// The type of OrderSettings.Orders, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IOrderReadiness?&gt;: 'OrderReadiness[]' from Venice.<br/>
		/// </remarks>
		public union OrdersUnion(IList<IDataContainer?>, IList<IOrderReadiness?>);

		/// <remarks>
		/// Orders: 'DataContainer[]' in MOHW, 'OrderReadiness[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		OrdersUnion Orders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
