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
	/// OptionRouteAssignment, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of PositionAssignment.opCodeEX: 36 in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IOptionRouteAssignment :
		IPositionAssignment
	{
		/// <remarks>
		/// optionRoute3: 'Int32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		int optionRoute3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// optionRoute1: 'Int32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 255 in Madden25.<br/>
		/// </remarks>
		int optionRoute1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// optionRoute2: 'Int32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		int optionRoute2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// optionRouteInfo: 'OptionRouteData[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IOptionRouteData> optionRouteInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
