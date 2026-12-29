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
	/// TimedDiscountItems, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface ITimedDiscountItems :
		IAsset
	{
		/// <remarks>
		/// Schedule: 'TimedDiscountItemInstance[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<ITimedDiscountItemInstance?> Schedule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
