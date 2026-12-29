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
	/// DefensePlayCallSituation, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IDefensePlayCallSituation :
		IDataContainer
	{
		/// <remarks>
		/// situation: 'Defense_PlayCallSituation' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		Defense_PlayCallSituation situation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// weight: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// supersimWeight: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		int supersimWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
