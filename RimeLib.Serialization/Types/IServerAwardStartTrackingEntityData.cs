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
	/// ServerAwardStartTrackingEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IServerAwardStartTrackingEntityData :
		IEntityData
	{
		/// <remarks>
		/// TargetContext: 'PersistenceContextObject' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPersistenceContextObject? TargetContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardKey: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string AwardKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTrackingEnabled: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ForceTrackingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
