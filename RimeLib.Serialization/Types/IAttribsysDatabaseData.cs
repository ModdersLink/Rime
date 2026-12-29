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
	/// AttribsysDatabaseData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAttribsysDatabaseData :
		IBCSettingsDatabaseData,
		IEntityData
	{
		/// <remarks>
		/// AttribsysDataCollection: 'AttribsysDataAssetsCollection' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAttribsysDataAssetsCollection? AttribsysDataCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttribsysCollection: 'AttribsysDataAssetsCollection' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAttribsysDataAssetsCollection? AttribsysCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
