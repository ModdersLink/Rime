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
	/// ClientKillSwitchCheckEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IClientKillSwitchCheckEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of ClientKillSwitchCheckEntityData.Category, which differs between games.
		/// </summary>
		/// <remarks>
		/// KillSwitchCategory: 'KillSwitchCategory' from Excalibur, Roboto.<br/>
		/// killSwitchCategory: 'killSwitchCategory' from Genesis.<br/>
		/// </remarks>
		public union CategoryUnion(KillSwitchCategory, killSwitchCategory);

		/// <remarks>
		/// Category: 'KillSwitchCategory' in Excalibur, Roboto, 'killSwitchCategory' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		CategoryUnion Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
