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
	/// ChallengeLocalisationMetaData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IChallengeLocalisationMetaData :
		IAsset
	{
		/// <remarks>
		/// Name: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		new string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hyperlinks: 'CString[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<string> Hyperlinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleString: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string TitleString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionString: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string DescriptionString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeTypeContextAsset: 'ChallengeTypeContext' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IChallengeTypeContext? ChallengeTypeContextAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShortDescriptionString: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		string ShortDescriptionString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
