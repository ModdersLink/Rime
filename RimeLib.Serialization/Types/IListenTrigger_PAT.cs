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
	/// ListenTrigger_PAT, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 89 in Madden25, 86 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_PAT :
		IListenTrigger
	{
		/// <remarks>
		/// WasSuccessful: 'OptionalBoolEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden25, Madden26.<br/>
		/// </remarks>
		OptionalBoolEnum WasSuccessful
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatType: 'PatTypeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		PatTypeEnum PatType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
