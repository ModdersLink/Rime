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
	/// FaceFXLineData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IFaceFXLineData :
		IEntityData
	{
		/// <remarks>
		/// Animation: 'FaceFXAnimRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFaceFXAnimRef? Animation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FaceFXAnimset: 'FaceFXAnimset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFaceFXAnimset? FaceFXAnimset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimName: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string AnimName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
