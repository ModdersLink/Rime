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
	/// SavedInputControlEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ISavedInputControlEntityData :
		IEntityData
	{
		/// <remarks>
		/// SetplayList: 'SavedInputSetplayList' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { SSDSetplayList: null } in FC25, FC26.<br/>
		/// </remarks>
		ISavedInputSetplayList SetplayList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInPlayback: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsInPlayback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
