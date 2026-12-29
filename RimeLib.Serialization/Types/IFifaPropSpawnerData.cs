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
	/// FifaPropSpawnerData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaPropSpawnerData :
		IFifaBaseSpawnerBaseData
	{
		/// <summary>
		/// The type of FifaPropSpawnerData.PropType, which differs between games.
		/// </summary>
		/// <remarks>
		/// FifaPropType: 'FifaPropType' from FC25.<br/>
		/// FifaPropPartType: 'FifaPropPartType' from FC26.<br/>
		/// </remarks>
		public union PropTypeUnion(FifaPropType, FifaPropPartType);

		/// <remarks>
		/// PropType: 'FifaPropType' in FC25, 'FifaPropPartType' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 174 in FC25, 1008 in FC26.<br/>
		/// </remarks>
		PropTypeUnion PropType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropId: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int PropId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
