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
	/// UInt64Provider_RandomFromList, declared in Beyond, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IUInt64Provider_RandomFromList :
		IUInt64Provider
	{
		/// <remarks>
		/// Generator: 'RandomNumberProvider' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IRandomNumberProvider? Generator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Options: 'UInt64Provider_RandomFromList_Option[]' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IUInt64Provider_RandomFromList_Option> Options
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvalidReturnValue: 'UInt64' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ulong InvalidReturnValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
