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
	/// BFUISquadOrderBase, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUISquadOrderBase :
		IDataContainer
	{
		/// <remarks>
		/// OrderIcon: 'SvgImage' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISvgImage? OrderIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrderColour: 'ColorListValue' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null } in Glacier.<br/>
		/// </remarks>
		IColorListValue OrderColour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadOrderType: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int SquadOrderType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
